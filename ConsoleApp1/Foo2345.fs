namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2345 =
    | Foo of Foo2344
    | Bar

[<RequireQualifiedAccess>]
module Foo2345 =
    let foo: Foo2345 = Foo2345.Foo Foo2344.foo

    let tryGetFoo (foo: Foo2345) : Foo2344 option =
        match foo with
        | Foo2345.Foo foo -> Some foo
        | Foo2345.Bar -> None
