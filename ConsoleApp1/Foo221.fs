namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo221 =
    | Foo of Foo220
    | Bar

[<RequireQualifiedAccess>]
module Foo221 =
    let foo: Foo221 = Foo221.Foo Foo220.foo

    let tryGetFoo (foo: Foo221) : Foo220 option =
        match foo with
        | Foo221.Foo foo -> Some foo
        | Foo221.Bar -> None
