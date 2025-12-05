namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9262 =
    | Foo of Foo9261
    | Bar

[<RequireQualifiedAccess>]
module Foo9262 =
    let foo: Foo9262 = Foo9262.Foo Foo9261.foo

    let tryGetFoo (foo: Foo9262) : Foo9261 option =
        match foo with
        | Foo9262.Foo foo -> Some foo
        | Foo9262.Bar -> None
