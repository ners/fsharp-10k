namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3004 =
    | Foo of Foo3003
    | Bar

[<RequireQualifiedAccess>]
module Foo3004 =
    let foo: Foo3004 = Foo3004.Foo Foo3003.foo

    let tryGetFoo (foo: Foo3004) : Foo3003 option =
        match foo with
        | Foo3004.Foo foo -> Some foo
        | Foo3004.Bar -> None
