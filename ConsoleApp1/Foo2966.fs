namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2966 =
    | Foo of Foo2965
    | Bar

[<RequireQualifiedAccess>]
module Foo2966 =
    let foo: Foo2966 = Foo2966.Foo Foo2965.foo

    let tryGetFoo (foo: Foo2966) : Foo2965 option =
        match foo with
        | Foo2966.Foo foo -> Some foo
        | Foo2966.Bar -> None
