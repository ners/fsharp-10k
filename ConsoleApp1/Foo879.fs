namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo879 =
    | Foo of Foo878
    | Bar

[<RequireQualifiedAccess>]
module Foo879 =
    let foo: Foo879 = Foo879.Foo Foo878.foo

    let tryGetFoo (foo: Foo879) : Foo878 option =
        match foo with
        | Foo879.Foo foo -> Some foo
        | Foo879.Bar -> None
