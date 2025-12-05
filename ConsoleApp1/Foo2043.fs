namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2043 =
    | Foo of Foo2042
    | Bar

[<RequireQualifiedAccess>]
module Foo2043 =
    let foo: Foo2043 = Foo2043.Foo Foo2042.foo

    let tryGetFoo (foo: Foo2043) : Foo2042 option =
        match foo with
        | Foo2043.Foo foo -> Some foo
        | Foo2043.Bar -> None
