namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8880 =
    | Foo of Foo8879
    | Bar

[<RequireQualifiedAccess>]
module Foo8880 =
    let foo: Foo8880 = Foo8880.Foo Foo8879.foo

    let tryGetFoo (foo: Foo8880) : Foo8879 option =
        match foo with
        | Foo8880.Foo foo -> Some foo
        | Foo8880.Bar -> None
