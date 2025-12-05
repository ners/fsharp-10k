namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo949 =
    | Foo of Foo948
    | Bar

[<RequireQualifiedAccess>]
module Foo949 =
    let foo: Foo949 = Foo949.Foo Foo948.foo

    let tryGetFoo (foo: Foo949) : Foo948 option =
        match foo with
        | Foo949.Foo foo -> Some foo
        | Foo949.Bar -> None
