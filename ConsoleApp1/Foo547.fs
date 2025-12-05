namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo547 =
    | Foo of Foo546
    | Bar

[<RequireQualifiedAccess>]
module Foo547 =
    let foo: Foo547 = Foo547.Foo Foo546.foo

    let tryGetFoo (foo: Foo547) : Foo546 option =
        match foo with
        | Foo547.Foo foo -> Some foo
        | Foo547.Bar -> None
