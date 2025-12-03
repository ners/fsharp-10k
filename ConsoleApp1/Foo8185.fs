namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8185 = Foo of Foo8184 | Bar

[<RequireQualifiedAccess>]
module Foo8185 =
    let foo: Foo8185 = Foo8185.Foo Foo8184.foo
