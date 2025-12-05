namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2949 =
    | Foo of Foo2948
    | Bar

[<RequireQualifiedAccess>]
module Foo2949 =
    let foo: Foo2949 = Foo2949.Foo Foo2948.foo

    let tryGetFoo (foo: Foo2949) : Foo2948 option =
        match foo with
        | Foo2949.Foo foo -> Some foo
        | Foo2949.Bar -> None
