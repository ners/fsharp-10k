namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8514 =
    | Foo of Foo8513
    | Bar

[<RequireQualifiedAccess>]
module Foo8514 =
    let foo: Foo8514 = Foo8514.Foo Foo8513.foo

    let tryGetFoo (foo: Foo8514) : Foo8513 option =
        match foo with
        | Foo8514.Foo foo -> Some foo
        | Foo8514.Bar -> None
