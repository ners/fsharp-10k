namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6406 =
    | Foo of Foo6405
    | Bar

[<RequireQualifiedAccess>]
module Foo6406 =
    let foo: Foo6406 = Foo6406.Foo Foo6405.foo

    let tryGetFoo (foo: Foo6406) : Foo6405 option =
        match foo with
        | Foo6406.Foo foo -> Some foo
        | Foo6406.Bar -> None
