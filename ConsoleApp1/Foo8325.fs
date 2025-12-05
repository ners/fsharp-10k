namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8325 =
    | Foo of Foo8324
    | Bar

[<RequireQualifiedAccess>]
module Foo8325 =
    let foo: Foo8325 = Foo8325.Foo Foo8324.foo

    let tryGetFoo (foo: Foo8325) : Foo8324 option =
        match foo with
        | Foo8325.Foo foo -> Some foo
        | Foo8325.Bar -> None
