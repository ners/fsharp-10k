namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo406 =
    | Foo of Foo405
    | Bar

[<RequireQualifiedAccess>]
module Foo406 =
    let foo: Foo406 = Foo406.Foo Foo405.foo

    let tryGetFoo (foo: Foo406) : Foo405 option =
        match foo with
        | Foo406.Foo foo -> Some foo
        | Foo406.Bar -> None
