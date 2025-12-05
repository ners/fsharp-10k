namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2905 =
    | Foo of Foo2904
    | Bar

[<RequireQualifiedAccess>]
module Foo2905 =
    let foo: Foo2905 = Foo2905.Foo Foo2904.foo

    let tryGetFoo (foo: Foo2905) : Foo2904 option =
        match foo with
        | Foo2905.Foo foo -> Some foo
        | Foo2905.Bar -> None
