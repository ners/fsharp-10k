namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6530 =
    | Foo of Foo6529
    | Bar

[<RequireQualifiedAccess>]
module Foo6530 =
    let foo: Foo6530 = Foo6530.Foo Foo6529.foo

    let tryGetFoo (foo: Foo6530) : Foo6529 option =
        match foo with
        | Foo6530.Foo foo -> Some foo
        | Foo6530.Bar -> None
