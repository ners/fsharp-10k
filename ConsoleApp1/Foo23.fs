namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo23 =
    | Foo of Foo22
    | Bar

[<RequireQualifiedAccess>]
module Foo23 =
    let foo: Foo23 = Foo23.Foo Foo22.foo

    let tryGetFoo (foo: Foo23) : Foo22 option =
        match foo with
        | Foo23.Foo foo -> Some foo
        | Foo23.Bar -> None
