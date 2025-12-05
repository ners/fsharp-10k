namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo559 =
    | Foo of Foo558
    | Bar

[<RequireQualifiedAccess>]
module Foo559 =
    let foo: Foo559 = Foo559.Foo Foo558.foo

    let tryGetFoo (foo: Foo559) : Foo558 option =
        match foo with
        | Foo559.Foo foo -> Some foo
        | Foo559.Bar -> None
