namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2899 =
    | Foo of Foo2898
    | Bar

[<RequireQualifiedAccess>]
module Foo2899 =
    let foo: Foo2899 = Foo2899.Foo Foo2898.foo

    let tryGetFoo (foo: Foo2899) : Foo2898 option =
        match foo with
        | Foo2899.Foo foo -> Some foo
        | Foo2899.Bar -> None
