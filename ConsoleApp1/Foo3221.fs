namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3221 =
    | Foo of Foo3220
    | Bar

[<RequireQualifiedAccess>]
module Foo3221 =
    let foo: Foo3221 = Foo3221.Foo Foo3220.foo

    let tryGetFoo (foo: Foo3221) : Foo3220 option =
        match foo with
        | Foo3221.Foo foo -> Some foo
        | Foo3221.Bar -> None
