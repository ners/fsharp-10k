namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2929 =
    | Foo of Foo2928
    | Bar

[<RequireQualifiedAccess>]
module Foo2929 =
    let foo: Foo2929 = Foo2929.Foo Foo2928.foo

    let tryGetFoo (foo: Foo2929) : Foo2928 option =
        match foo with
        | Foo2929.Foo foo -> Some foo
        | Foo2929.Bar -> None
