namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8062 = Foo of Foo8061 | Bar

[<RequireQualifiedAccess>]
module Foo8062 =
    let foo: Foo8062 = Foo8062.Foo Foo8061.foo
