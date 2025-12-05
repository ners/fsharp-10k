namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo150 =
    | Foo of Foo149
    | Bar

[<RequireQualifiedAccess>]
module Foo150 =
    let foo: Foo150 = Foo150.Foo Foo149.foo

    let tryGetFoo (foo: Foo150) : Foo149 option =
        match foo with
        | Foo150.Foo foo -> Some foo
        | Foo150.Bar -> None
