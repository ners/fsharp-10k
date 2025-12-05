namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4068 =
    | Foo of Foo4067
    | Bar

[<RequireQualifiedAccess>]
module Foo4068 =
    let foo: Foo4068 = Foo4068.Foo Foo4067.foo

    let tryGetFoo (foo: Foo4068) : Foo4067 option =
        match foo with
        | Foo4068.Foo foo -> Some foo
        | Foo4068.Bar -> None
