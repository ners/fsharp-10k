namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8570 = Foo of Foo8569 | Bar

[<RequireQualifiedAccess>]
module Foo8570 =
    let foo: Foo8570 = Foo8570.Foo Foo8569.foo
