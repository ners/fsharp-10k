namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8062 =
    | Foo of Foo8061
    | Bar

[<RequireQualifiedAccess>]
module Foo8062 =
    let foo: Foo8062 = Foo8062.Foo Foo8061.foo

    let tryGetFoo (foo: Foo8062) : Foo8061 option =
        match foo with
        | Foo8062.Foo foo -> Some foo
        | Foo8062.Bar -> None
