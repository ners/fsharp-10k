namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2859 =
    | Foo of Foo2858
    | Bar

[<RequireQualifiedAccess>]
module Foo2859 =
    let foo: Foo2859 = Foo2859.Foo Foo2858.foo

    let tryGetFoo (foo: Foo2859) : Foo2858 option =
        match foo with
        | Foo2859.Foo foo -> Some foo
        | Foo2859.Bar -> None
