namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8097 = Foo of Foo8096 | Bar

[<RequireQualifiedAccess>]
module Foo8097 =
    let foo: Foo8097 = Foo8097.Foo Foo8096.foo
