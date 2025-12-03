namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8184 = Foo of Foo8183 | Bar

[<RequireQualifiedAccess>]
module Foo8184 =
    let foo: Foo8184 = Foo8184.Foo Foo8183.foo
