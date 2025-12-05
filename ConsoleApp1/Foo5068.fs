namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5068 =
    | Foo of Foo5067
    | Bar

[<RequireQualifiedAccess>]
module Foo5068 =
    let foo: Foo5068 = Foo5068.Foo Foo5067.foo

    let tryGetFoo (foo: Foo5068) : Foo5067 option =
        match foo with
        | Foo5068.Foo foo -> Some foo
        | Foo5068.Bar -> None
