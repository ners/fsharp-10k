namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8326 = Foo of Foo8325 | Bar

[<RequireQualifiedAccess>]
module Foo8326 =
    let foo: Foo8326 = Foo8326.Foo Foo8325.foo
