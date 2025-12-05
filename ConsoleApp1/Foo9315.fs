namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9315 =
    | Foo of Foo9314
    | Bar

[<RequireQualifiedAccess>]
module Foo9315 =
    let foo: Foo9315 = Foo9315.Foo Foo9314.foo

    let tryGetFoo (foo: Foo9315) : Foo9314 option =
        match foo with
        | Foo9315.Foo foo -> Some foo
        | Foo9315.Bar -> None
