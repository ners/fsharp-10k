namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8569 = Foo of Foo8568 | Bar

[<RequireQualifiedAccess>]
module Foo8569 =
    let foo: Foo8569 = Foo8569.Foo Foo8568.foo
