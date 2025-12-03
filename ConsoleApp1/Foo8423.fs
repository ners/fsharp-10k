namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8423 = Foo of Foo8422 | Bar

[<RequireQualifiedAccess>]
module Foo8423 =
    let foo: Foo8423 = Foo8423.Foo Foo8422.foo
