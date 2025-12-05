namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1039 =
    | Foo of Foo1038
    | Bar

[<RequireQualifiedAccess>]
module Foo1039 =
    let foo: Foo1039 = Foo1039.Foo Foo1038.foo

    let tryGetFoo (foo: Foo1039) : Foo1038 option =
        match foo with
        | Foo1039.Foo foo -> Some foo
        | Foo1039.Bar -> None
