namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2344 =
    | Foo of Foo2343
    | Bar

[<RequireQualifiedAccess>]
module Foo2344 =
    let foo: Foo2344 = Foo2344.Foo Foo2343.foo

    let tryGetFoo (foo: Foo2344) : Foo2343 option =
        match foo with
        | Foo2344.Foo foo -> Some foo
        | Foo2344.Bar -> None
