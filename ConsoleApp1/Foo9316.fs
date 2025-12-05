namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9316 =
    | Foo of Foo9315
    | Bar

[<RequireQualifiedAccess>]
module Foo9316 =
    let foo: Foo9316 = Foo9316.Foo Foo9315.foo

    let tryGetFoo (foo: Foo9316) : Foo9315 option =
        match foo with
        | Foo9316.Foo foo -> Some foo
        | Foo9316.Bar -> None
