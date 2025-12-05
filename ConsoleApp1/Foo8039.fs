namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8039 =
    | Foo of Foo8038
    | Bar

[<RequireQualifiedAccess>]
module Foo8039 =
    let foo: Foo8039 = Foo8039.Foo Foo8038.foo

    let tryGetFoo (foo: Foo8039) : Foo8038 option =
        match foo with
        | Foo8039.Foo foo -> Some foo
        | Foo8039.Bar -> None
