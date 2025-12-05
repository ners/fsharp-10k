namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo982 =
    | Foo of Foo981
    | Bar

[<RequireQualifiedAccess>]
module Foo982 =
    let foo: Foo982 = Foo982.Foo Foo981.foo

    let tryGetFoo (foo: Foo982) : Foo981 option =
        match foo with
        | Foo982.Foo foo -> Some foo
        | Foo982.Bar -> None
