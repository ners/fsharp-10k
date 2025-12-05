namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo628 =
    | Foo of Foo627
    | Bar

[<RequireQualifiedAccess>]
module Foo628 =
    let foo: Foo628 = Foo628.Foo Foo627.foo

    let tryGetFoo (foo: Foo628) : Foo627 option =
        match foo with
        | Foo628.Foo foo -> Some foo
        | Foo628.Bar -> None
