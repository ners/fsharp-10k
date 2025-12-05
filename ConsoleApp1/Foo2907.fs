namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2907 =
    | Foo of Foo2906
    | Bar

[<RequireQualifiedAccess>]
module Foo2907 =
    let foo: Foo2907 = Foo2907.Foo Foo2906.foo

    let tryGetFoo (foo: Foo2907) : Foo2906 option =
        match foo with
        | Foo2907.Foo foo -> Some foo
        | Foo2907.Bar -> None
