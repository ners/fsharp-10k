namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2838 =
    | Foo of Foo2837
    | Bar

[<RequireQualifiedAccess>]
module Foo2838 =
    let foo: Foo2838 = Foo2838.Foo Foo2837.foo

    let tryGetFoo (foo: Foo2838) : Foo2837 option =
        match foo with
        | Foo2838.Foo foo -> Some foo
        | Foo2838.Bar -> None
