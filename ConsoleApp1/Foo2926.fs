namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2926 =
    | Foo of Foo2925
    | Bar

[<RequireQualifiedAccess>]
module Foo2926 =
    let foo: Foo2926 = Foo2926.Foo Foo2925.foo

    let tryGetFoo (foo: Foo2926) : Foo2925 option =
        match foo with
        | Foo2926.Foo foo -> Some foo
        | Foo2926.Bar -> None
