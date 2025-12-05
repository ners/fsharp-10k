namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo22 =
    | Foo of Foo21
    | Bar

[<RequireQualifiedAccess>]
module Foo22 =
    let foo: Foo22 = Foo22.Foo Foo21.foo

    let tryGetFoo (foo: Foo22) : Foo21 option =
        match foo with
        | Foo22.Foo foo -> Some foo
        | Foo22.Bar -> None
