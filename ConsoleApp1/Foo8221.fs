namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8221 =
    | Foo of Foo8220
    | Bar

[<RequireQualifiedAccess>]
module Foo8221 =
    let foo: Foo8221 = Foo8221.Foo Foo8220.foo

    let tryGetFoo (foo: Foo8221) : Foo8220 option =
        match foo with
        | Foo8221.Foo foo -> Some foo
        | Foo8221.Bar -> None
