namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4879 =
    | Foo of Foo4878
    | Bar

[<RequireQualifiedAccess>]
module Foo4879 =
    let foo: Foo4879 = Foo4879.Foo Foo4878.foo

    let tryGetFoo (foo: Foo4879) : Foo4878 option =
        match foo with
        | Foo4879.Foo foo -> Some foo
        | Foo4879.Bar -> None
