namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo745 =
    | Foo of Foo744
    | Bar

[<RequireQualifiedAccess>]
module Foo745 =
    let foo: Foo745 = Foo745.Foo Foo744.foo

    let tryGetFoo (foo: Foo745) : Foo744 option =
        match foo with
        | Foo745.Foo foo -> Some foo
        | Foo745.Bar -> None
