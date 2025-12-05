namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2083 =
    | Foo of Foo2082
    | Bar

[<RequireQualifiedAccess>]
module Foo2083 =
    let foo: Foo2083 = Foo2083.Foo Foo2082.foo

    let tryGetFoo (foo: Foo2083) : Foo2082 option =
        match foo with
        | Foo2083.Foo foo -> Some foo
        | Foo2083.Bar -> None
