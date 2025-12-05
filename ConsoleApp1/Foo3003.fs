namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3003 =
    | Foo of Foo3002
    | Bar

[<RequireQualifiedAccess>]
module Foo3003 =
    let foo: Foo3003 = Foo3003.Foo Foo3002.foo

    let tryGetFoo (foo: Foo3003) : Foo3002 option =
        match foo with
        | Foo3003.Foo foo -> Some foo
        | Foo3003.Bar -> None
