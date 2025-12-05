namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo880 =
    | Foo of Foo879
    | Bar

[<RequireQualifiedAccess>]
module Foo880 =
    let foo: Foo880 = Foo880.Foo Foo879.foo

    let tryGetFoo (foo: Foo880) : Foo879 option =
        match foo with
        | Foo880.Foo foo -> Some foo
        | Foo880.Bar -> None
