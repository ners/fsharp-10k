namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9427 =
    | Foo of Foo9426
    | Bar

[<RequireQualifiedAccess>]
module Foo9427 =
    let foo: Foo9427 = Foo9427.Foo Foo9426.foo

    let tryGetFoo (foo: Foo9427) : Foo9426 option =
        match foo with
        | Foo9427.Foo foo -> Some foo
        | Foo9427.Bar -> None
