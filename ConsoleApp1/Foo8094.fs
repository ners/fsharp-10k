namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8094 =
    | Foo of Foo8093
    | Bar

[<RequireQualifiedAccess>]
module Foo8094 =
    let foo: Foo8094 = Foo8094.Foo Foo8093.foo

    let tryGetFoo (foo: Foo8094) : Foo8093 option =
        match foo with
        | Foo8094.Foo foo -> Some foo
        | Foo8094.Bar -> None
