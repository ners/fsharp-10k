namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8185 =
    | Foo of Foo8184
    | Bar

[<RequireQualifiedAccess>]
module Foo8185 =
    let foo: Foo8185 = Foo8185.Foo Foo8184.foo

    let tryGetFoo (foo: Foo8185) : Foo8184 option =
        match foo with
        | Foo8185.Foo foo -> Some foo
        | Foo8185.Bar -> None
