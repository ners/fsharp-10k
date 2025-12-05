namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2858 =
    | Foo of Foo2857
    | Bar

[<RequireQualifiedAccess>]
module Foo2858 =
    let foo: Foo2858 = Foo2858.Foo Foo2857.foo

    let tryGetFoo (foo: Foo2858) : Foo2857 option =
        match foo with
        | Foo2858.Foo foo -> Some foo
        | Foo2858.Bar -> None
