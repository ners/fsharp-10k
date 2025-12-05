namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8068 =
    | Foo of Foo8067
    | Bar

[<RequireQualifiedAccess>]
module Foo8068 =
    let foo: Foo8068 = Foo8068.Foo Foo8067.foo

    let tryGetFoo (foo: Foo8068) : Foo8067 option =
        match foo with
        | Foo8068.Foo foo -> Some foo
        | Foo8068.Bar -> None
