namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8093 =
    | Foo of Foo8092
    | Bar

[<RequireQualifiedAccess>]
module Foo8093 =
    let foo: Foo8093 = Foo8093.Foo Foo8092.foo

    let tryGetFoo (foo: Foo8093) : Foo8092 option =
        match foo with
        | Foo8093.Foo foo -> Some foo
        | Foo8093.Bar -> None
