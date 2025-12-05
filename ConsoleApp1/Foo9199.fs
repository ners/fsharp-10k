namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9199 =
    | Foo of Foo9198
    | Bar

[<RequireQualifiedAccess>]
module Foo9199 =
    let foo: Foo9199 = Foo9199.Foo Foo9198.foo

    let tryGetFoo (foo: Foo9199) : Foo9198 option =
        match foo with
        | Foo9199.Foo foo -> Some foo
        | Foo9199.Bar -> None
