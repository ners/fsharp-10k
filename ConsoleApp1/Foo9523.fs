namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9523 =
    | Foo of Foo9522
    | Bar

[<RequireQualifiedAccess>]
module Foo9523 =
    let foo: Foo9523 = Foo9523.Foo Foo9522.foo

    let tryGetFoo (foo: Foo9523) : Foo9522 option =
        match foo with
        | Foo9523.Foo foo -> Some foo
        | Foo9523.Bar -> None
