namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8906 =
    | Foo of Foo8905
    | Bar

[<RequireQualifiedAccess>]
module Foo8906 =
    let foo: Foo8906 = Foo8906.Foo Foo8905.foo

    let tryGetFoo (foo: Foo8906) : Foo8905 option =
        match foo with
        | Foo8906.Foo foo -> Some foo
        | Foo8906.Bar -> None
