namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9261 =
    | Foo of Foo9260
    | Bar

[<RequireQualifiedAccess>]
module Foo9261 =
    let foo: Foo9261 = Foo9261.Foo Foo9260.foo

    let tryGetFoo (foo: Foo9261) : Foo9260 option =
        match foo with
        | Foo9261.Foo foo -> Some foo
        | Foo9261.Bar -> None
