namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2950 =
    | Foo of Foo2949
    | Bar

[<RequireQualifiedAccess>]
module Foo2950 =
    let foo: Foo2950 = Foo2950.Foo Foo2949.foo

    let tryGetFoo (foo: Foo2950) : Foo2949 option =
        match foo with
        | Foo2950.Foo foo -> Some foo
        | Foo2950.Bar -> None
