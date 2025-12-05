namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9419 =
    | Foo of Foo9418
    | Bar

[<RequireQualifiedAccess>]
module Foo9419 =
    let foo: Foo9419 = Foo9419.Foo Foo9418.foo

    let tryGetFoo (foo: Foo9419) : Foo9418 option =
        match foo with
        | Foo9419.Foo foo -> Some foo
        | Foo9419.Bar -> None
